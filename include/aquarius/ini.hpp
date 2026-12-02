#pragma once
#include <boost/property_tree/ini_parser.hpp>
#include <boost/property_tree/ptree.hpp>

namespace aquarius
{
	using ptree = boost::property_tree::ptree;

	inline std::shared_ptr<ptree> read_ini(const std::string& path)
	{
		auto tree = std::make_shared<ptree>();

		boost::property_tree::read_ini(path, *tree);

		return tree;
	}

	inline void write_ini(const std::string& path, std::shared_ptr<ptree> tree)
	{
		boost::property_tree::write_ini(path, *tree);
	}
}